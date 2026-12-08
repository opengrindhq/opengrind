class Solution {
    public List<String> sortByReversedCharacters(String[] strings) {
        List<String> result = new ArrayList<>(Arrays.asList(strings));
        result.sort(Comparator.comparing((String s) -> new StringBuilder(s).reverse().toString()));
        return result;
    }
}
