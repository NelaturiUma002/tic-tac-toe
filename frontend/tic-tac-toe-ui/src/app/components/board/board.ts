import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Game } from '../../models/game.model';

@Component({
  selector: 'app-board',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './board.html',
  styleUrl: './board.css'
})
export class BoardComponent {

  @Input({ required: true })
  game!: Game;

  @Output()
  cellClicked = new EventEmitter<{ row: number, column: number }>();

  clickCell(row: number, column: number): void {

    if (this.game.board[row][column] != null)
      return;

    if (this.game.status !== 0)
      return;

    this.cellClicked.emit({
      row,
      column
    });
  }
}