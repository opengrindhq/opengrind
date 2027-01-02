#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> studentsAboveCutoff(vector<string>& names, vector<int>& scores) {
        vector<pair<string, int>> students;
        for (size_t j = 0; j < names.size(); j++) students.push_back({names[j], scores[j]});
        size_t i = 0;
        while (i < students.size()) {
            int score = students[i].second;
            if (score > 80) {
                i++;
            } else {
                students.erase(students.begin() + i); // everyone after this place moves one place left
            }
        }
        vector<string> left;
        for (auto& student : students) left.push_back(student.first);
        return left;
    }
};
