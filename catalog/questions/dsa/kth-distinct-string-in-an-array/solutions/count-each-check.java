class Solution {
    public String kthDistinct(String[] arr, int k) {
        int found = 0;
        for (String word : arr) {
            int copies = 0;
            for (String other : arr) { // reads the whole array
                if (other.equals(word)) {
                    copies++;
                }
            }
            if (copies == 1) {
                found++;
                if (found == k) {
                    return word;
                }
            }
        }
        return "";
    }
}
