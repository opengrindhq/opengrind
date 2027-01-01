class Solution {
    public int countDistinctDigitNumbers(int n) {
        int count = 0;
        for (int x = 1; x <= n; x++) {
            String text = Integer.toString(x);
            boolean[] seen = new boolean[10];
            boolean distinct = true;
            for (char digit : text.toCharArray()) {
                if (seen[digit - '0']) {
                    distinct = false;
                }
                seen[digit - '0'] = true;
            }
            if (distinct) {
                count++;
            }
        }
        return count;
    }
}
