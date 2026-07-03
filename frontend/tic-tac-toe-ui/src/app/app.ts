import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import { BoardComponent } from './components/board/board';

import { GameService } from './services/game.service';
import { Game } from './models/game.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    BoardComponent
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  game?: Game;

  private gameService = inject(GameService);

  ngOnInit(): void {

    this.gameService.createGame(1).subscribe({

      next: (response) => {

        this.game = response;

      },

      error: (err) => {

        console.error(err);

      }

    });

  }

  move(row: number, column: number): void {

    if (!this.game)
      return;

    this.gameService.makeMove(this.game.id, row, column)
      .subscribe({

        next: (response) => {

          this.game = response;

        },

        error: (err) => {

          console.error(err);

        }

      });

  }

}