class Solution {
    private static boolean isPalindrome(long v) {
        String s = Long.toString(v);
        return new StringBuilder(s).reverse().toString().equals(s);
    }

    public int superpalindromesInRange(String left, String right) {
        long low = Long.parseLong(left), high = Long.parseLong(right);
        int count = 0;
        long root = 1;
        while (root * root <= high) {
            long square = root * root;
            boolean rootSame = isPalindrome(root);
            boolean squareSame = isPalindrome(square);
            if (square >= low && rootSame && squareSame) count++;
            root++;
        }
        return count;
    }
}
