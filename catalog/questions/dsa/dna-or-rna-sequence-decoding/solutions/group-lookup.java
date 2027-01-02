class Solution {
    public String decodeSequence(String s) {
        String head = s.substring(0, 3);
        String kind = head.equals("000") ? "DNA" : "RNA";
        String table = " ACGTU";
        StringBuilder decoded = new StringBuilder();
        for (int i = 3; i < s.length(); i += 3) {
            int end = i + 3;
            String block = s.substring(i, end);
            int number = Integer.parseInt(block, 2);
            char letter = table.charAt(number);
            decoded.append(letter);
        }
        return kind + ": " + decoded;
    }
}
