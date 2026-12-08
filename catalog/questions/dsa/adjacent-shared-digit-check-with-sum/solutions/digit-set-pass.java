class Solution {
    public long[] auditIds(long[] ids) {
        long verified = 1, total = 0;
        Set<Character> previous = null;
        for (long value : ids) {
            total += value;
            Set<Character> digits = new HashSet<>();
            for (char c : Long.toString(value).toCharArray()) {
                digits.add(c);
            }
            if (previous != null) {
                boolean shared = false;
                for (char c : digits) {
                    if (previous.contains(c)) shared = true;
                }
                if (!shared) verified = 0;
            }
            previous = digits;
        }
        return new long[] {verified, total};
    }
}
