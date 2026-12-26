#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int countStudents(vector<int>& students, vector<int>& sandwiches) {
        deque<int> line(students.begin(), students.end());
        int top = 0;
        int refused = 0;
        // Once everyone still in line has refused the same sandwich, nothing can change.
        while (refused < (int)line.size()) {
            int student = line.front();
            line.pop_front();
            if (student == sandwiches[top]) {
                top++;
                refused = 0;
            } else {
                line.push_back(student);
                refused++;
            }
        }
        return (int)line.size();
    }
};
