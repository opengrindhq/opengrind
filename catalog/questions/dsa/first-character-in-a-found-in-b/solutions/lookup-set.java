class Solution {
    public int firstSharedIndex(String a, String b) {
        Set<Character> seen = new HashSet<>();
        for (char c : b.toCharArray()) seen.add(c);
        for (int i = 0; i < a.length(); i++) {
            if (seen.contains(a.charAt(i))) return i;
        }
        return -1;
    }
}
