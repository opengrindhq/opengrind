import java.util.regex.Pattern;

/**
 * Player ids: which names the board takes, and how two of them compare.
 *
 * <p>The game client sends a player's id with every score. Ids are compared exactly as sent, so "Ana"
 * and "ana" are two players. Keeping one player on one id is the game's job, not the board's.
 */
final class Names {
    static final int MAX_LENGTH = 20;
    private static final Pattern ID = Pattern.compile("[A-Za-z0-9_-]+");

    private Names() {}

    /** True for an id of 1 to 20 letters, digits, underscores or hyphens. */
    static boolean isValid(String name) {
        return name != null && !name.isEmpty() && name.length() <= MAX_LENGTH && ID.matcher(name).matches();
    }

    /** The id cut to fit a column of the support console. */
    static String shorten(String name, int width) {
        if (name.length() <= width) return name;
        return name.substring(0, width - 1) + "~";
    }
}
