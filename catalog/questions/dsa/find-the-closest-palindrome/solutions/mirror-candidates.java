class Solution {
    private static long pow10Of(int k) {
        long p = 1;
        for (int i = 0; i < k; i++) p *= 10;
        return p;
    }

    public String nearestPalindromic(String n) {
        int length = n.length();
        long x = Long.parseLong(n);
        int half = (length + 1) / 2;
        // The largest number with one digit fewer, and the smallest palindrome with one digit more.
        long shorter = pow10Of(length - 1) - 1;
        long longer = pow10Of(length) + 1;
        List<String> candidates = new ArrayList<>(List.of(Long.toString(shorter), Long.toString(longer)));
        long prefix = Long.parseLong(n.substring(0, half));
        for (long left = prefix - 1; left <= prefix + 1; left++) {
            String front = Long.toString(left);
            if (front.length() != half) continue;
            // On an odd length the middle digit is not copied.
            String back = new StringBuilder(front.substring(0, length / 2)).reverse().toString();
            String mirror = front + back;
            candidates.add(mirror);
        }
        long nearest = shorter;
        for (String text : candidates) {
            long candidate = Long.parseLong(text);
            long gap = Math.abs(candidate - x);
            long bestGap = Math.abs(nearest - x);
            if (gap == 0) continue;
            if (gap < bestGap || (gap == bestGap && candidate < nearest)) nearest = candidate;
        }
        return Long.toString(nearest);
    }
}
