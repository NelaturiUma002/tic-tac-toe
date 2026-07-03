import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Game } from '../models/game.model';
import { Scoreboard } from '../models/scoreboard.model';

@Injectable({
  providedIn: 'root'
})
export class GameService {

  api = "https://localhost:7001/api";

  constructor(private http: HttpClient) { }

  createGame(mode:number):Observable<Game>{

    return this.http.post<Game>(`${this.api}/games`,{
      mode:mode
    });

  }

  getGame(id:string):Observable<Game>{

    return this.http.get<Game>(`${this.api}/games/${id}`);

  }

  makeMove(id:string,row:number,column:number):Observable<Game>{

    return this.http.post<Game>(`${this.api}/games/${id}/moves`,{
      row,
      column
    });

  }

  undo(id:string){

    return this.http.post<Game>(`${this.api}/games/${id}/undo`,{});

  }

  resetGame(id:string){

    return this.http.post<Game>(`${this.api}/games/${id}/reset`,{});

  }

  getScoreboard(){

    return this.http.get<Scoreboard>(`${this.api}/scoreboard`);

  }

  resetScoreboard(){

    return this.http.post(`${this.api}/scoreboard/reset`,{});

  }

}