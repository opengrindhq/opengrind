import java.util.List;

interface Die {
    /** How many squares these faces move a player, or -1 if they are not a roll of this die. */
    int steps(List<Integer> values);
}
