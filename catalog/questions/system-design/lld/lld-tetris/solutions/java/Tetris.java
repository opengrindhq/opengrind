/** The class the tests call. It only passes calls along to the game. */
class Tetris {
    private Game game;

    public Tetris(int width, int height, int seed) {
        game = new Game(width, height, seed);
    }

    public boolean left() {
        return game.left();
    }

    public boolean right() {
        return game.right();
    }

    public boolean rotate() {
        return game.rotate();
    }

    public boolean down() {
        return game.down();
    }

    public int drop() {
        return game.drop();
    }

    public String row(int r) {
        return game.row(r);
    }

    public String current() {
        return game.current();
    }

    public String nextPiece() {
        return game.nextPiece();
    }

    public int lines() {
        return game.lines();
    }

    public String status() {
        return game.status();
    }

    public boolean pause() {
        return game.pause();
    }

    public boolean resume() {
        return game.resume();
    }

    public String save() {
        return game.recording().text();
    }

    public boolean load(String text) {
        Recording recording = Recording.parse(text);
        if (recording == null) {
            return false;
        }
        game = recording.replay();
        return true;
    }
}
