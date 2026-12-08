class Solution {
    public List<String> reverseStrings(List<String> strings) {
        List<String> result = new ArrayList<>();
        for (String s : strings) {
            Stack<Character> stack = new Stack<>();
            for (char c : s.toCharArray()) stack.push(c);
            StringBuilder out = new StringBuilder();
            while (!stack.isEmpty()) out.append(stack.pop());
            result.add(out.toString());
        }
        return result;
    }
}
