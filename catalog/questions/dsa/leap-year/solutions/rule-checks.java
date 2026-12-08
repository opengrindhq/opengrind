class Solution {
    public List<String> checkLeapYears(int[] years) {
        List<String> out = new ArrayList<>();
        for (int y : years) {
            boolean leap = y % 400 == 0 || (y % 4 == 0 && y % 100 != 0);
            out.add(leap ? "Yes" : "No");
        }
        return out;
    }
}
