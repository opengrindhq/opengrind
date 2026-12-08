class Solution {
    public List<String> generatePalindromes(String s) {
        TreeMap<Character, Integer> half = new TreeMap<>();
        for (char ch : s.toCharArray()) half.merge(ch, 1, Integer::sum);
        String middle = "";
        int odd = 0;
        for (Map.Entry<Character, Integer> entry : half.entrySet()) {
            int k = entry.getValue();
            if (k % 2 == 1) {
                odd++;
                middle = String.valueOf(entry.getKey());
            }
            entry.setValue(k / 2);
        }
        List<String> result = new ArrayList<>();
        if (odd > 1) return result;
        build(half, s.length() / 2, new StringBuilder(), middle, result);
        return result;
    }

    private void build(TreeMap<Character, Integer> half, int target, StringBuilder left, String middle, List<String> result) {
        if (left.length() == target) {
            String reversed = new StringBuilder(left).reverse().toString();
            result.add(left.toString() + middle + reversed);
            return;
        }
        for (Map.Entry<Character, Integer> entry : half.entrySet()) {
            int k = entry.getValue();
            if (k == 0) continue;
            entry.setValue(k - 1);
            left.append(entry.getKey());
            build(half, target, left, middle, result);
            left.setLength(left.length() - 1);
            entry.setValue(k);
        }
    }
}
