class Solution {
    public List<String> generatePalindromes(String s) {
        TreeMap<Character, Integer> counts = new TreeMap<>();
        for (char ch : s.toCharArray()) counts.merge(ch, 1, Integer::sum);
        TreeMap<Character, Integer> half = new TreeMap<>();
        String middle = "";
        int odd = 0;
        for (Map.Entry<Character, Integer> entry : counts.entrySet()) {
            char ch = entry.getKey();
            int count = entry.getValue();
            int pairs = count / 2;
            half.put(ch, pairs);
            if (count % 2 == 1) {
                odd++;
                middle = String.valueOf(ch);
            }
        }
        List<String> result = new ArrayList<>();
        if (odd > 1) return result;
        int target = s.length() / 2;
        build(half, target, new StringBuilder(), middle, result);
        return result;
    }

    private void build(TreeMap<Character, Integer> half, int target, StringBuilder left, String middle, List<String> result) {
        if (left.length() == target) {
            String right = new StringBuilder(left).reverse().toString();
            String palindrome = left + middle + right;
            result.add(palindrome);
            return;
        }
        List<Character> choices = new ArrayList<>();
        for (Map.Entry<Character, Integer> entry : half.entrySet()) {
            if (entry.getValue() > 0) choices.add(entry.getKey());
        }
        for (char ch : choices) {
            half.put(ch, half.get(ch) - 1);
            left.append(ch);
            build(half, target, left, middle, result);
            left.setLength(left.length() - 1);
            half.put(ch, half.get(ch) + 1);
        }
    }
}
