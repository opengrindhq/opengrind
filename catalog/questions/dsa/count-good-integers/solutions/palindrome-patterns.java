class Solution {
    private static long factorial(int m) {
        long result = 1;
        for (int i = 2; i <= m; i++) result *= i;
        return result;
    }

    private static long arrangements(int[] counts) {
        int total = 0;
        for (int c : counts) total += c;
        long result = factorial(total);
        for (int c : counts) result /= factorial(c);
        return result;
    }

    public long countGoodIntegers(int n, int k) {
        int half = (n + 1) / 2;
        int low = 1;
        for (int i = 1; i < half; i++) low *= 10;
        int high = low * 10;
        Set<List<Integer>> patterns = new HashSet<>();
        for (int first = low; first < high; first++) {
            String s = Integer.toString(first);
            String head = n % 2 == 1 ? s.substring(0, s.length() - 1) : s;
            String palindrome = s + new StringBuilder(head).reverse().toString();
            if (Long.parseLong(palindrome) % k == 0) {
                int[] counts = new int[10];
                for (char ch : palindrome.toCharArray()) counts[ch - '0']++;
                List<Integer> key = new ArrayList<>();
                for (int c : counts) key.add(c);
                patterns.add(key);
            }
        }
        long total = 0;
        for (List<Integer> key : patterns) {
            int[] counts = new int[10];
            for (int d = 0; d < 10; d++) counts[d] = key.get(d);
            total += arrangements(counts);
            if (counts[0] > 0) {
                counts[0]--;
                total -= arrangements(counts);
            }
        }
        return total;
    }
}
