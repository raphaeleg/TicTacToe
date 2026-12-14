# TicTacToe
Classic Tic Tac Toe with exposed AI decision logic. Built with Unity 6. <a href="https://raphaeleg.itch.io/tictactoe">Play at itch.io</a>.

## Controls

<table><tbody><tr><td>Click slots</td><td>Chose the slot to assign as 'O'</td></tr><tr><td>Slide Volume Bar</td><td>Change sound effect volume.</td></tr><tr><td>Restart Game</td><td>Start a new game</td></tr><tr><td>Quit Game (Windows only)</td><td>Quit the application</td></tr></tbody></table>

## External Assets<a href="https://pixabay.com/sound-effects/technology-lose-sound-619417/" target="_blank"><br></a></strong></p>
<ul><li><a href="https://pixabay.com/sound-effects/film-special-effects-computer-mouse-click-352734/" target="_blank">Computer Mouse Click by Universfield</a></li><li><a href="https://pixabay.com/sound-effects/technology-lose-sound-619417/" target="_blank">lose sound by u_lao9czi52e</a></li><li><a href="https://pixabay.com/sound-effects/technology-correct-answer-toy-bi-bling-476370/" target="_blank">correct answer bli-bling by u_o8xh7gwsrj</a></li><li><a href="https://www.flaticon.com/free-icon/volume-up_12184419?term=volume+control&amp;page=1&amp;position=6&amp;origin=tag&amp;related_id=12184419" target="_blank">Volume up by Cap Cool</a></li></ul>

## Technical Details
Opponent AI uses primitive Minimax with Alpha-beta pruning. Each decision exposes the top 3 moves the AI would pick, with a count of how many nodes it has examined to get to this solution.

Future development will consider expansion of Tic-Tac-Toe board, for more complex decision making and more advanced AI decision logic and pruning, but is generally a simple project.
