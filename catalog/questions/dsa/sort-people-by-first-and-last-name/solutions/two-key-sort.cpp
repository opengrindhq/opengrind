#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> sortPeople(vector<vector<string>>& people) {
        vector<vector<string>> result = people;
        sort(result.begin(), result.end(), [](const vector<string>& a, const vector<string>& b) {
            if (a[0] != b[0]) return a[0] < b[0];
            return a[1] < b[1];
        });
        return result;
    }
};
