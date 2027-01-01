class Solution {
    // Every n-digit palindrome divisible by k. The first half decides the rest.
    private static List<String> kPalindromes(int n, int k) {
        int half = (n + 1) / 2;
        int low = 1;
        for (int i = 1; i < half; i++) low *= 10;
        List<String> found = new ArrayList<>();
        for (int first = low; first < low * 10; first++) {
            String s = Integer.toString(first);
            String back = s.substring(0, n / 2);
            String palindrome = s + new StringBuilder(back).reverse().toString();
            if (Long.parseLong(palindrome) % k == 0) found.add(palindrome);
        }
        return found;
    }

    private static long factorial(int m) {
        long result = 1;
        for (int i = 2; i <= m; i++) result *= i;
        return result;
    }

    // How many different orders these digits have. Equal digits can trade places unseen.
    private static long arrangements(String digits) {
        int[] counts = new int[10];
        for (char d : digits.toCharArray()) counts[d - '0']++;
        long result = factorial(digits.length());
        for (int c : counts) result /= factorial(c);
        return result;
    }

    public long countGoodIntegers(int n, int k) {
        Map<String, Long> numbers = new HashMap<>();
        long total = 0;
        for (String palindrome : kPalindromes(n, k)) {
            char[] inOrder = palindrome.toCharArray();
            Arrays.sort(inOrder);
            String digits = new String(inOrder);
            if (numbers.containsKey(digits)) continue;
            long orders = arrangements(digits);
            // Sorted digits start with their smallest. With a 0 fixed in front, the rest can take any order.
            long zeroFirst = digits.charAt(0) == '0' ? arrangements(digits.substring(1)) : 0;
            numbers.put(digits, orders - zeroFirst);
            total += orders - zeroFirst;
        }
        return total;
    }
}
