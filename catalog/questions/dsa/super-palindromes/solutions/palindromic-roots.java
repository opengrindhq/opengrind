class Solution {
    private static boolean isPalindrome(long v) {
        String s = Long.toString(v);
        return new StringBuilder(s).reverse().toString().equals(s);
    }

    // Every palindrome up to the limit, sorted. Each one is a first half mirrored, in even or odd length.
    private static List<Long> palindromesUpTo(long limit) {
        List<Long> found = new ArrayList<>();
        for (long half = 1; half < 100000; half++) {
            String s = Long.toString(half);
            String reversed = new StringBuilder(s).reverse().toString();
            long even = Long.parseLong(s + reversed);
            long odd = Long.parseLong(s + reversed.substring(1));
            if (even <= limit) found.add(even);
            if (odd <= limit) found.add(odd);
        }
        Collections.sort(found);
        return found;
    }

    public int superpalindromesInRange(String left, String right) {
        long low = Long.parseLong(left), high = Long.parseLong(right);
        int count = 0;
        // A root with 9 digits or fewer is enough: its square has at most 18 digits.
        for (long root : palindromesUpTo(1000000000L)) {
            long square = root * root;
            if (square > high) break;
            if (square >= low && isPalindrome(square)) count++;
        }
        return count;
    }
}
