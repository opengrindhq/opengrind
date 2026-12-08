class Solution {
    public List<String> duplicateCharacters(String s) {
        int[] count = new int[256];
        List<Character> order = new ArrayList<>();
        for (char c : s.toCharArray()) {
            if (count[c]++ == 0) order.add(c);
        }
        List<String> result = new ArrayList<>();
        for (char c : order) {
            if (count[c] > 1) result.add(c + " " + count[c]);
        }
        return result;
    }
}
