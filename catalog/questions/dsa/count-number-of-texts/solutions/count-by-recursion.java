class Solution {
    private static final long MOD = 1000000007L;

    public int countTexts(String pressedKeys) {
        return (int) ways(pressedKeys, 0);
    }

    // The messages that the presses from start to the end can spell.
    private long ways(String pressedKeys, int start) {
        int n = pressedKeys.length();
        if (start == n) {
            return 1;  // nothing is left: the message is finished, which is one way
        }
        char key = pressedKeys.charAt(start);
        int longest = (key == '7' || key == '9') ? 4 : 3;
        long total = 0;
        for (int length = 1; length <= longest; length++) {
            int end = start + length;
            if (end > n || pressedKeys.charAt(end - 1) != key) {
                break;  // no more presses of this key
            }
            String letter = pressedKeys.substring(start, end);  // the presses that make the first letter
            long rest = ways(pressedKeys, end);  // the messages the presses after it can spell
            total += rest;
        }
        long count = total % MOD;
        return count;
    }
}
