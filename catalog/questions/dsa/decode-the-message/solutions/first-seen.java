class Solution {
    public String decodeMessage(String key, String message) {
        char[] plainOf = new char[128];
        char next = 'a';
        for (char ch : key.toCharArray()) {
            // Only the first appearance of a letter sets its place. Spaces take no place.
            if (ch != ' ' && plainOf[ch] == 0) {
                plainOf[ch] = next++;
            }
        }
        StringBuilder out = new StringBuilder();
        for (char ch : message.toCharArray()) {
            out.append(ch == ' ' ? ch : plainOf[ch]);
        }
        return out.toString();
    }
}
