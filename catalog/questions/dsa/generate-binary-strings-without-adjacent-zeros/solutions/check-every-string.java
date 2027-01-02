class Solution {
    public List<String> validStrings(int n) {
        List<String> result = new ArrayList<>();
        for (int number = 0; number < (1 << n); number++) {
            StringBuilder text = new StringBuilder();
            for (int i = n - 1; i >= 0; i--) {
                text.append((number & (1 << i)) != 0 ? '1' : '0');
            }
            // The place of the first two zeros side by side, or -1.
            int pair = text.indexOf("00");
            if (pair == -1) result.add(text.toString());
        }
        return result;
    }
}
