#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s, int k) {
        vector<pair<char, int>> runs;
        for (char ch : s) {
            if (!runs.empty() && runs.back().first == ch) {
                runs.back().second++;
                if (runs.back().second == k) {
                    runs.pop_back();
                }
            } else {
                runs.push_back({ch, 1});
            }
        }
        string out;
        for (const auto& run : runs) {
            out.append(run.second, run.first);
        }
        return out;
    }
};
