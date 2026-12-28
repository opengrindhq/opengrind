#include <vector>
using namespace std;

class Solution {
public:
    int shortestMissingSequence(vector<int>& rolls, int k) {
        int length = 1;
        while (true) {
            vector<int> seq(length, 1);
            do {
                vector<int> taken = takeInOrder(rolls, seq);
                if ((int)taken.size() < length) return length;
            } while (nextSequence(seq, k));
            length++;
        }
    }

private:
    // The positions that give seq's faces, each at its first chance. Stops short if a face runs out.
    vector<int> takeInOrder(const vector<int>& rolls, const vector<int>& seq) {
        vector<int> taken;
        for (int i = 0; i < (int)rolls.size(); i++) {
            if (rolls[i] == seq[taken.size()]) {
                taken.push_back(i);
                if (taken.size() == seq.size()) break;
            }
        }
        return taken;
    }

    // Counts seq up by one, like a number whose digits run from 1 to k. False after the last one.
    bool nextSequence(vector<int>& seq, int k) {
        for (int place = (int)seq.size() - 1; place >= 0; place--) {
            if (seq[place] < k) {
                seq[place]++;
                return true;
            }
            seq[place] = 1;
        }
        return false;
    }
};
