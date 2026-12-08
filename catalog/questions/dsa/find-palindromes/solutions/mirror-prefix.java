class Solution {
    public List<Integer> findPalindromes(int n) {
        List<Integer> result = new ArrayList<>();
        int maxLength = String.valueOf(n).length();
        for (int length = 1; length <= maxLength; length++) {
            int half = (length + 1) / 2;
            long low = 1;
            for (int i = 1; i < half; i++) low *= 10;
            long high = low * 10;
            for (long prefix = low; prefix < high; prefix++) {
                String digits = String.valueOf(prefix);
                String tail = length % 2 == 1 ? digits.substring(0, digits.length() - 1) : digits;
                long value = Long.parseLong(digits + new StringBuilder(tail).reverse().toString());
                if (value > n) break;
                result.add((int) value);
            }
        }
        return result;
    }
}
