class Solution {
    public String defangIPaddr(String address) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < address.length(); i++) {
            char ch = address.charAt(i);
            if (ch == '.') {
                out.append("[.]");
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
