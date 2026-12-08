class Solution {
    public String alternatingCase(String s) {
        StringBuilder sb = new StringBuilder();
        int count = 0;
        for (char c : s.toCharArray()) {
            if (Character.isLetter(c)) {
                sb.append(count % 2 == 0 ? Character.toLowerCase(c) : Character.toUpperCase(c));
                count++;
            } else {
                sb.append(c);
            }
        }
        return sb.toString();
    }
}
