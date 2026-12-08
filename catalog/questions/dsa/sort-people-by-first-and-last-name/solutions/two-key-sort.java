class Solution {
    public String[][] sortPeople(String[][] people) {
        String[][] result = people.clone();
        Arrays.sort(result, (a, b) -> {
            int c = a[0].compareTo(b[0]);
            return c != 0 ? c : a[1].compareTo(b[1]);
        });
        return result;
    }
}
