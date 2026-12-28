#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxDepthAfterSplit(string seq) {
        int depth = 0;  // pairs open right now
        vector<int> answer;
        answer.reserve(seq.size());
        for (char c : seq) {
            int level;
            if (c == '(') {
                level = depth;  // pairs already open around it
                depth++;
            } else {
                depth--;
                level = depth;  // pairs still open around it
            }
            int group = level % 2;
            answer.push_back(group);
        }
        return answer;
    }
};
