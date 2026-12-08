import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** A saved game: the board's size, the seed and the inputs. Never the board itself, which the inputs rebuild. */
record Recording(int width, int height, long seed, String inputs) {
    private static final Pattern FORMAT = Pattern.compile("([0-9]{1,10}) ([0-9]{1,10}) ([0-9]{1,10}):([LRCDH]*)");

    /** The recording in text such as 6 8 42:LLH, or null when it is malformed or out of range. */
    static Recording parse(String text) {
        Matcher m = FORMAT.matcher(text);
        if (!m.matches()) {
            return null;
        }
        long width = Long.parseLong(m.group(1));
        long height = Long.parseLong(m.group(2));
        long seed = Long.parseLong(m.group(3));
        if (width < 4 || width > 12 || height < 4 || height > 24 || seed > 2147483647L) {
            return null;
        }
        return new Recording((int) width, (int) height, seed, m.group(4));
    }

    String text() {
        return width + " " + height + " " + seed + ":" + inputs;
    }

    Game replay() {
        Game game = new Game(width, height, seed);
        for (char letter : inputs.toCharArray()) {
            game.press(letter);
        }
        return game;
    }
}
