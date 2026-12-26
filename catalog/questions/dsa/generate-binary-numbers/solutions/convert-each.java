class Solution {
    public List<String> generateBinaryNumbers(int n) {
        List<String> result = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            result.add(Integer.toBinaryString(i));
        }
        return result;
    }
}
