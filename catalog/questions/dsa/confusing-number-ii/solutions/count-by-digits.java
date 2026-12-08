class Solution {
    public int countConfusingNumbers(int n) {
        String digits = Integer.toString(n);
        int length = digits.length();
        long[] power = new long[12];
        power[0] = 1;
        for (int i = 1; i < 12; i++) power[i] = power[i - 1] * 5;

        long turnable = 0;
        for (int size = 1; size < length; size++) turnable += 4 * power[size - 1];
        int[] valid = {0, 1, 6, 8, 9};
        boolean allTurnable = true;
        for (int i = 0; i < length; i++) {
            int d = digits.charAt(i) - '0';
            int smaller = 0;
            for (int x : valid) {
                if (x < d && !(i == 0 && x == 0)) smaller++;
            }
            turnable += smaller * power[length - i - 1];
            if (!isTurnable(d)) {
                allTurnable = false;
                break;
            }
        }
        if (allTurnable) turnable++;

        long same = 0;
        for (int size = 1; size <= length; size++) {
            for (String text : mirrored(size)) {
                if (text.charAt(0) != '0' && Long.parseLong(text) <= n) same++;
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

    // Numbers of this many digits, as text, that read the same after turning.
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
