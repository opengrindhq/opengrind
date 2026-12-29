#include <string>
using namespace std;

class Solution {
public:
    string encodeString(string s) {
        return shortest(s);
    }

private:
    string shortest(const string& piece) {
        int size = piece.size();
        string best = piece;
        // Cut the piece in two, and encode each side on its own.
        for (int cut = 1; cut < size; cut++) {
            string left = shortest(piece.substr(0, cut));
            string right = shortest(piece.substr(cut));
            string joined = left + right;
            if (joined.size() < best.size()) best = joined;
        }
        // Write the whole piece as one part, repeated.
        for (int part = 1; part < size; part++) {
            if (size % part != 0) continue;
            string whole;
            for (int copy = 0; copy < size / part; copy++) whole += piece.substr(0, part);
            if (whole == piece) {
                string repeated = to_string(size / part) + "[" + shortest(piece.substr(0, part)) + "]";
                if (repeated.size() < best.size()) best = repeated;
            }
        }
        return best;
    }
};
