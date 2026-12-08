import java.util.ArrayList;
import java.util.List;

/** Runs the turns: the die says how far, the board where the move ends, the turn order who goes next. */
class Game {
    private final Board board;
    private final List<Player> players = new ArrayList<>();
    private final TurnOrder turns;
    private Die die = new DiceCup(1, 6);
    private Player wonBy = null;

    Game(Board board, int count) {
        this.board = board;
        for (int number = 1; number <= count; number++) {
            players.add(new Player(number));
        }
        turns = new TurnOrder(count);
    }

    Player play(List<Integer> values) {
        if (wonBy != null) {
            return null;
        }
        int steps = die.steps(values);
        if (steps < 0) {
            return null;
        }
        Player player = players.get(turns.current());
        int target = player.square + steps;
        if (target <= board.size) {
            player.square = board.landOn(target);
        }
        if (player.square == board.size) {
            wonBy = player;
        } else {
            turns.advance(steps);
        }
        return player;
    }

    Player player(int number) {
        return number >= 1 && number <= players.size() ? players.get(number - 1) : null;
    }

    Player current() {
        return wonBy != null ? null : players.get(turns.current());
    }

    Player winner() {
        return wonBy;
    }

    boolean useDice(int count, int faces) {
        if (!DiceCup.fits(count, faces)) {
            return false;
        }
        die = new DiceCup(count, faces);
        return true;
    }

    boolean setExtraTurn(int total) {
        if (total < 0) {
            return false;
        }
        turns.setExtraOn(total);
        return true;
    }
}
