class Solution {
    public String decodeSequence(String s) {
        String kind = s.startsWith("000") ? "DNA" : "RNA";
        String table = " ACGTU";
        StringBuilder decoded = new StringBuilder();
        for (int i = 3; i < s.length(); i += 3) {
            decoded.append(table.charAt(Integer.parseInt(s.substring(i, i + 3), 2)));
        }
        return kind + ": " + decoded;
    }
}
