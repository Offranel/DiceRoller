using System;
using System.Collections.Generic;
using System.Text;

namespace DiceRoller;
/// <summary>
/// Represents a die used in games or simulations,
/// with a configurable number of sides.
/// </summary>
/// <remarks>The <see cref="Die"/> classmodels a standard die, 
/// allowing the number of sides to be specified  This can be used for games,
/// random number generation, or other scenarios requiring dice rolls
/// </remarks>

public class Die
{
    private const byte MAX_SIDES = 20;
    private static readonly Random rand = new ();
    /// <summary>
    /// Initializes a new instance of the <see cref="Die"/> class 
    /// with the specified number of sides.
    /// </summary>
    /// <param name="numSides"></param>
    /// The number of sides for the die. Must be greater than zero and up to <see cref="MAX_SIDES"/>
    /// </param>
    /// <exception cref ="ArgumentOutOfRangeException"> Thrown when invalid number of sides is provided </exception>
    /// </exception>
    public Die(byte numSides) 
    { 
        if(numSides == 0 || numSides > MAX_SIDES)
        {
            throw new ArgumentOutOfRangeException(nameof(numSides)
                , $"{nameof(numSides)} must be greater than 0 and less than or equal to {MAX_SIDES + 1}");
        }
        NumberOfSides = numSides;

        // Forces the die to start as a random number 
        Roll();
    }
    /// <summary>
    /// Gets the number of sides of the die.
    /// </summary>
    public byte NumberOfSides { get; init; }
    //https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/init

    /// <summary>
    /// The current face up value for the die.
    /// </summary>

    public byte FaceUpValue { get;  private set; }

    /// <summary>
    /// Simulates rolling the die and returns the resulting face up value.
    /// </summary>
    /// <remarks>The face up value is randomly determined based on the number of sides of die. The value
    /// is updated internally and can retrieved using the <see cref="FaceUpValue"/> property.</remarks>
    /// <returns>A byte representing the face up value of the die after roll. The value will be between 1 and the number of sides of the die.</returns>

    public byte  Roll()

    {
        
        FaceUpValue = Convert.ToByte( rand.Next(1, NumberOfSides + 1));
        return FaceUpValue;
    }
 }
    

