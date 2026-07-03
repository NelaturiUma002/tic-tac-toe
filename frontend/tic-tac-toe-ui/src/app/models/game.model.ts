export interface CellPosition {
  row: number;
  column: number;
}

export interface Move {
  moveNumber: number;
  player: number;
  row: number;
  column: number;
}

export interface Game {

  id: string;

  board: (string | null)[][];

  currentPlayer: number;

  mode: number;

  status: number;

  winner: number | null;

  moveHistory: Move[];

  winningCells: CellPosition[];

  scoreUpdated: boolean;
}