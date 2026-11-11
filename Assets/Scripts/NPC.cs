using UnityEngine;

public class NPC : SpeakBlock
{

    static readonly int walk_right_hash = Animator.StringToHash("knight_walking_right");
    static readonly int walk_up_hash = Animator.StringToHash("knight_walking_up");
    static readonly int walk_left_hash = Animator.StringToHash("knight_walking_left");
    static readonly int walk_down_hash = Animator.StringToHash("knight_walking_down");

}
