class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countSteppingNumbers(String low, String high) {
        long count = 0;
        for (int first = 1; first <= 9; first++) {
            long found = grow(String.valueOf(first), low, high);
            count = (count + found) % MOD;
        }
        return (int) count;
    }

    // How many stepping numbers in the range begin with number, itself included.
    private long grow(String number, String low, String high) {
        if (isAbove(number, high)) {
            return 0; // adding digits only makes it larger
        }
        long found = isAbove(low, number) ? 0 : 1;
        int last = number.charAt(number.length() - 1) - '0';
        if (last > 0) {
            found += grow(number + (last - 1), low, high);
        }
        if (last < 9) {
            found += grow(number + (last + 1), low, high);
        }
        return found;
    }

    // Neither has a leading zero, so the longer one is larger.
    private boolean isAbove(String a, String b) {
        if (a.length() != b.length()) {
            return a.length() > b.length();
        }
        return a.compareTo(b) > 0;
    }
}
