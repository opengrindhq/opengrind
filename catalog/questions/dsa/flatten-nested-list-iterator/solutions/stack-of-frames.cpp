class NestedIterator {
public:
    NestedIterator(vector<NestedInteger>& nestedList) : root(nestedList) {
        frames.push_back(Frame{&root, 0});
    }

    bool hasNext() {
        while (!frames.empty()) {
            Frame& top = frames.back();
            if (top.at == top.items->size()) {
                frames.pop_back();
                continue;
            }
            const NestedInteger& item = (*top.items)[top.at];
            if (item.isInteger()) return true;
            top.at++;
            frames.push_back(Frame{&item.getList(), 0});
        }
        return false;
    }

    int next() {
        hasNext();
        Frame& top = frames.back();
        return (*top.items)[top.at++].getInteger();
    }

private:
    struct Frame {
        const vector<NestedInteger>* items;
        size_t at;
    };
    vector<NestedInteger> root;  // a copy, so the frames never point into the caller's list
    vector<Frame> frames;
};
