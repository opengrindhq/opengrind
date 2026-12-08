#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findNumbers(vector<int>& nums) {
        set<int> found;
        for (int n : nums) {
            string s = to_string(n);
            if (s.find('1') != string::npos && s.find('2') != string::npos && s.find('3') != string::npos) {
                found.insert(n);
            }
        }
        return vector<int>(found.begin(), found.end());
    }
};
