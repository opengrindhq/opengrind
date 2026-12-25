import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int countStudents(int[] students, int[] sandwiches) {
        Deque<Integer> line = new ArrayDeque<>();
        for (int student : students) line.addLast(student);
        int top = 0;
        int refused = 0;
        // Once everyone still in line has refused the same sandwich, nothing can change.
        while (refused < line.size()) {
            int student = line.removeFirst();
            if (student == sandwiches[top]) {
                top++;
                refused = 0;
            } else {
                line.addLast(student);
                refused++;
            }
        }
        return line.size();
    }
}
