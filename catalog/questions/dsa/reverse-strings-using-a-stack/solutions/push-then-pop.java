class Solution {
    public List<String> reverseStrings(List<String> strings) {
        List<String> result = new ArrayList<>();
        for (String s : strings) {
            Stack<Character> stack = new Stack<>();
            StringBuilder out = new StringBuilder();
            for (char ch : s.toCharArray()) stack.push(ch);
            while (!stack.isEmpty()) out.append(stack.pop());
            result.add(out.toString());
        }
        return result;
    }
}
