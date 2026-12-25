class Solution {
    public long numberOfPowerfulInt(long start, long finish, int limit, String s) {
        long count = 0;
        for (long x = start; x <= finish; x++) {
            String text = Long.toString(x);
            boolean powerful = text.endsWith(s);
            for (int k = 0; k < text.length(); k++) {
                if (text.charAt(k) - '0' > limit) {
                    powerful = false;
                }
            }
            if (powerful) {
                count += 1;
            }
        }
        return count;
    }
}
