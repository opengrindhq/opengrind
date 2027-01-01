class Solution {
    public int minimizedStringLength(String s) {
        Set<Character> seen = new HashSet<>();
        for (char letter : s.toCharArray()) {
            // Each letter can be cut to one copy, and that last copy can never be deleted.
            // A set keeps one of each, so adding a repeat changes nothing.
            seen.add(letter);
        }
        return seen.size();
    }
}
