#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> filterBranch(vector<string>& records) {
        vector<string> out;
        for (const string& line : records) {
            size_t first = line.find(',');
            size_t second = line.find(',', first + 1);
            string sid = line.substr(0, first);
            string name = line.substr(first + 1, second - first - 1);
            string branch = line.substr(second + 1);
            if (branch == "Foundry") {
                out.push_back("ID: " + sid + ", Name: " + name + ", Branch: " + branch);
            }
        }
        if (out.empty()) {
            out.push_back("No students found in the Foundry branch.");
        }
        return out;
    }
};
