class Solution {
    public List<String> duplicateCharacters(String s) {
        int[] counts = new int[256];
        // The characters in the order they first appear.
        List<Character> order = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            if (counts[ch]++ == 0) order.add(ch);
        }
        List<String> result = new ArrayList<>();
        for (char ch : order) {
            int n = counts[ch];
            if (n > 1) result.add(ch + " " + n);
        }
        return result;
    }
}
