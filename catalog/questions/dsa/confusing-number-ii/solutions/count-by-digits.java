class Solution {
    public int countConfusingNumbers(int n) {
        String digits = Integer.toString(n);
        int length = digits.length();
        long[] power = new long[12];
        power[0] = 1;
        for (int i = 1; i < 12; i++) power[i] = power[i - 1] * 5;

        // Every number from 1 to n whose digits are all turnable.
        // Shorter numbers: the first digit is 1, 6, 8 or 9, and each later digit is any of the five.
        long shorter = 0;
        for (int size = 1; size < length; size++) shorter += 4 * power[size - 1];
        long turnable = shorter;
        int[] valid = {0, 1, 6, 8, 9};
        boolean allTurnable = true;
        for (int i = 0; i < length; i++) {
            int d = digits.charAt(i) - '0';
            int smaller = 0;
            for (int x : valid) {
                if (x < d && !(i == 0 && x == 0)) smaller++;
            }
            long free = power[length - i - 1];
            long block = smaller * free;
            turnable += block;
            if (!isTurnable(d)) {
                allTurnable = false;
                break;
            }
        }
        if (allTurnable) turnable++;

        // Turnable numbers that turn into themselves are not confusing.
        long same = 0;
        for (int size = 1; size <= length; size++) {
            for (String text : mirrored(size)) {
                boolean inRange = text.charAt(0) != '0' && Long.parseLong(text) <= n;
                if (inRange) same++;
            }
        }
        return (int) (turnable - same);
    }

    private static boolean isTurnable(int d) {
        return d == 0 || d == 1 || d == 6 || d == 8 || d == 9;
    }

    private static char turn(char c) {
        if (c == '6') return '9';
        if (c == '9') return '6';
        return c;
    }

    // Every text of this many digits that turns into itself. The first digit fixes the last one.
    private static List<String> mirrored(int size) {
        List<String> out = new ArrayList<>();
        if (size == 0) {
            out.add("");
            return out;
        }
        if (size == 1) {
            out.add("0");
            out.add("1");
            out.add("8");
            return out;
        }
        List<String> inner = mirrored(size - 2);
        char[] outer = {'0', '1', '6', '8', '9'};
        for (char a : outer) {
            for (String middle : inner) {
                out.add(a + middle + turn(a));
            }
        }
        return out;
    }
}
