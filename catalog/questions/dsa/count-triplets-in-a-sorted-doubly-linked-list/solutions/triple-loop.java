import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countTriplets(Node head, int x) {
        List<Integer> values = new ArrayList<>();
        for (Node node = head; node != null; node = node.next) values.add(node.val);
        int count = 0;
        int n = values.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    if ((long) values.get(i) + values.get(j) + values.get(k) == x) count++;
                }
            }
        }
        return count;
    }
}
