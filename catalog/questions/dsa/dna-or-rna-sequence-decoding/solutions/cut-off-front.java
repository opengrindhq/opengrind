class Solution {
    public String decodeSequence(String s) {
        String head = s.substring(0, 3);
        String kind = head.equals("000") ? "DNA" : "RNA";
        StringBuilder decoded = new StringBuilder();
        String rest = s.substring(3);
        while (!rest.isEmpty()) {
            String block = rest.substring(0, 3);
            if (block.equals("001")) {
                decoded.append('A');
            } else if (block.equals("010")) {
                decoded.append('C');
            } else if (block.equals("011")) {
                decoded.append('G');
            } else if (block.equals("100")) {
                decoded.append('T');
            } else {
                decoded.append('U');
            }
            rest = rest.substring(3);
        }
        return kind + ": " + decoded;
    }
}
