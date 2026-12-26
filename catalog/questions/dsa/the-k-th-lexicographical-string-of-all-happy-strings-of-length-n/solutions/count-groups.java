class Solution {
    public String getHappyString(int n, int k) {
        // Three choices for the first letter, then two at each later place.
        int total = 3 * (1 << (n - 1));
        if (k > total) return "";
        int skip = k - 1;  // strings that come before the answer
        StringBuilder result = new StringBuilder();
        char prev = ' ';
        for (int remaining = n - 1; remaining >= 0; remaining--) {
            int size = 1 << remaining;  // strings under each letter allowed here
            List<Character> choices = new ArrayList<>();  // all three at the first place, two after it
            for (char c : "abc".toCharArray()) {
                if (c != prev) choices.add(c);
            }
            int group = skip / size;  // whole blocks to pass
            skip %= size;  // what is left to skip inside the next block
            prev = choices.get(group);
            result.append(prev);
        }
        return result.toString();
    }
}
