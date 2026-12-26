class Solution {
    public String decodeMessage(String key, String message) {
        char[] plainOf = new char[128];
        char next = 'a';
        for (char keyCh : key.toCharArray()) {
            // Only the first appearance of a letter gets a plain letter. Repeats and spaces get none.
            if (keyCh != ' ' && plainOf[keyCh] == 0) {
                plainOf[keyCh] = next++;
            }
        }
        StringBuilder decoded = new StringBuilder();
        for (char ch : message.toCharArray()) {
            decoded.append(ch == ' ' ? ch : plainOf[ch]);
        }
        return decoded.toString();
    }
}
