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

    // Each different order of the digits, once: put the next digit into every gap.
    private static Set<String> everyOrder(String digits) {
        Set<String> orders = new HashSet<>();
        orders.add("");
        for (char d : digits.toCharArray()) {
            Set<String> longer = new HashSet<>();
            for (String order : orders) {
                for (int gap = 0; gap <= order.length(); gap++) {
                    longer.add(order.substring(0, gap) + d + order.substring(gap));
                }
            }
            orders = longer;
        }
        return orders;
    }

    public long countGoodIntegers(int n, int k) {
        Set<String> good = new HashSet<>();
        for (String palindrome : kPalindromes(n, k)) {
            for (String order : everyOrder(palindrome)) {
                if (order.charAt(0) != '0') good.add(order);
            }
        }
        return good.size();
    }
}
