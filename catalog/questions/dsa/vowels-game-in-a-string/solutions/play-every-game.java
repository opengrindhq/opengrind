class Solution {
    public boolean doesAliceWin(String s) {
        return winner(s, "Alice").equals("Alice");
    }

    // Who wins with `rest` left and `mover` to move, when both play as well as they can.
    private String winner(String rest, String mover) {
        String other = mover.equals("Alice") ? "Bob" : "Alice";
        int parity = mover.equals("Alice") ? 1 : 0;
        for (int start = 0; start < rest.length(); start++) {
            int held = 0; // vowels in rest[start..end]
            for (int end = start; end < rest.length(); end++) {
                if ("aeiou".indexOf(rest.charAt(end)) >= 0) held++;
                if (held % 2 == parity) {
                    String after = rest.substring(0, start) + rest.substring(end + 1);
                    if (winner(after, other).equals(mover)) return mover;
                }
            }
        }
        return other;
    }
}
