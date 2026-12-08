class Solution {
    public int[] goodStrings(String[] strings) {
        int[] result = new int[strings.length];
        for (int i = 0; i < strings.length; i++) {
            Set<Character> distinct = new HashSet<>();
            for (char c : strings[i].toCharArray()) {
                distinct.add(c);
            }
            result[i] = distinct.size() % 2 == strings[i].length() % 2 ? 1 : 0;
        }
        return result;
    }
}
