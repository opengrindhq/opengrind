class Solution {
    public String tenthLine(String text) {
        String[] lines = text.split("\n", -1);  // -1 keeps empty pieces at the end
        return lines.length > 9 ? lines[9] : "";
    }
}
