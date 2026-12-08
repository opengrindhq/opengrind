class Solution {
    public String convertDateToBinary(String date) {
        String[] parts = date.split("-");
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < parts.length; i++) {
            if (i > 0) {
                out.append('-');
            }
            out.append(Integer.toBinaryString(Integer.parseInt(parts[i])));
        }
        return out.toString();
    }
}
