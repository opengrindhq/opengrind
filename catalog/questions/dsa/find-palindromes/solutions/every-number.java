class Solution {
    public List<Integer> findPalindromes(int n) {
        List<Integer> result = new ArrayList<>();
        for (int value = 1; value <= n; value++) {
            String text = String.valueOf(value);
            if (text.equals(new StringBuilder(text).reverse().toString())) {
                result.add(value);
            }
        }
        return result;
    }
}
