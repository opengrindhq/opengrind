#include <vector>
using namespace std;

class Solution {
public:
    int countStudents(vector<int>& students, vector<int>& sandwiches) {
        int count[2] = {0, 0};
        for (int s : students) count[s]++;
        for (size_t i = 0; i < sandwiches.size(); i++) {
            if (count[sandwiches[i]] == 0) return (int)(students.size() - i);
            count[sandwiches[i]]--;
        }
        return 0;
    }
};
