class Solution {
    public boolean reorderedPowerOf2(int n) {
        String digits = String.valueOf(n);
        return build(digits, new boolean[digits.length()], new StringBuilder());
    }

    private boolean build(String digits, boolean[] used, StringBuilder arrangement) {
        if (arrangement.length() == digits.length()) {
            if (arrangement.charAt(0) == '0') return false;
            long value = Long.parseLong(arrangement.toString());
            long rest = value & (value - 1); // value with its lowest 1 bit taken away
            return rest == 0;
        }
        for (int i = 0; i < digits.length(); i++) {
            if (used[i]) continue;
            used[i] = true;
            arrangement.append(digits.charAt(i));
            if (build(digits, used, arrangement)) return true;
            arrangement.deleteCharAt(arrangement.length() - 1);
            used[i] = false;
        }
        return false;
    }
}
