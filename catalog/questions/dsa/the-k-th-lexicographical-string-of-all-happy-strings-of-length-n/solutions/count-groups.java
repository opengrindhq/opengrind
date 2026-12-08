class Solution {
    public String getHappyString(int n, int k) {
        // Each first letter starts a group of 2^(n-1) valid strings.
        int total = 3 * (1 << (n - 1));
        if (k > total) return "";
        int idx = k - 1;
        int block = 1 << (n - 1);
        char first = "abc".charAt(idx / block);
        idx %= block;
        StringBuilder result = new StringBuilder();
        result.append(first);
        char prev = first;
        for (int remaining = n - 2; remaining >= 0; remaining--) {
            // After the first letter, each position has two allowed letters, and 2^remaining strings under each.
            int size = 1 << remaining;
            List<Character> choices = new ArrayList<>();
            for (char c : "abc".toCharArray()) {
                if (c != prev) choices.add(c);
            }
            char next = choices.get(idx / size);
            idx %= size;
            result.append(next);
            prev = next;
        }
        return result.toString();
    }
}
